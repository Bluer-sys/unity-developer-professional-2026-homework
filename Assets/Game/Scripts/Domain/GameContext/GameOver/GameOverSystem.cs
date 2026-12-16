using Unity.Burst;
using Unity.Entities;

namespace Game
{
	[BurstCompile, UpdateAfter(typeof(HealthEmptySystem)), UpdateBefore(typeof(DeathCooldownSystem))]
	public partial struct GameOverSystem : ISystem
	{
		public void OnCreate(ref SystemState state)
		{
			state.RequireForUpdate<GameRunningTag>();
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState state)
		{
			state.Dependency.Complete();

			bool playerBaseDestroyed = false;
			bool enemyBaseDestroyed = false;

			foreach ((RefRO<Team> team, RefRO<Health> health) in SystemAPI.Query<RefRO<Team>, RefRO<Health>>()
				.WithAll<Base>())
			{
				if (!health.ValueRO.IsDead())
					continue;

				if (team.ValueRO.value == TeamType.Blue)
					playerBaseDestroyed = true;
				else if (team.ValueRO.value == TeamType.Red)
					enemyBaseDestroyed = true;
			}

			if (!playerBaseDestroyed && !enemyBaseDestroyed)
				return;

			Entity gameContext = SystemAPI.GetSingletonEntity<GameState>();
			SystemAPI.SetComponent(gameContext, new GameState
			{
				value = playerBaseDestroyed ? GameStatus.Loss : GameStatus.Win
			});
			
			SystemAPI.SetComponentEnabled<GameOverEvent>(gameContext, true);
			state.EntityManager.RemoveComponent<GameRunningTag>(gameContext);
		}
	}
}
