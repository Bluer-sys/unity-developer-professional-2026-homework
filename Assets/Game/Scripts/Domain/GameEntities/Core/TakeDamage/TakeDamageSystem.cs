using Unity.Burst;
using Unity.Entities;

namespace Game
{
	[BurstCompile, UpdateAfter(typeof(ProjectileSystem))]
	public partial struct TakeDamageSystem : ISystem
	{
		public void OnCreate(ref SystemState state)
		{
			state.RequireForUpdate<GameState>();
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState state)
		{
			if (!SystemAPI.GetSingleton<GameState>().IsRunning)
				return;

			foreach ((
						 RefRW<Health> health,
						 DynamicBuffer<TakeDamageRequest> requests,
						 DynamicBuffer<TakeDamageEvent> events,
						 RefRO<ArmorMultiplier> armor
					 ) in SystemAPI.Query<
						 RefRW<Health>,
						 DynamicBuffer<TakeDamageRequest>,
						 DynamicBuffer<TakeDamageEvent>,
						 RefRO<ArmorMultiplier>>())
			{
				for (var i = 0; i < requests.Length && health.ValueRO.IsAlive(); i++)
				{
					TakeDamageRequest request = requests[i];
					int damage = HealthUseCase.GetDamageAfterArmor(request.damage, armor.ValueRO);

					health.ValueRW.Reduce(damage);

					events.Add(new TakeDamageEvent
					{
						damage = damage,
						instigator = request.instigator
					});
				}

				requests.Clear();
			}
		}
	}
}
