using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace Game
{
	[BurstCompile]
	public partial struct AttackCooldownSystem : ISystem
	{
		public void OnCreate(ref SystemState state)
		{
			state.RequireForUpdate<GameRunningTag>();
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState state)
		{
			float deltaTime = SystemAPI.Time.DeltaTime;

			foreach (RefRW<AttackCooldown> cooldown in SystemAPI.Query<RefRW<AttackCooldown>>())
				cooldown.ValueRW.time = math.max(cooldown.ValueRW.time - deltaTime, 0);
		}
	}
}
