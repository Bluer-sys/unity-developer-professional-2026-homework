using Unity.Burst;
using Unity.Entities;

namespace Game
{
	[BurstCompile, UpdateInGroup(typeof(CleanupSystemGroup))]
	public partial struct AttackEventCleanup : ISystem
	{
		[BurstCompile]
		public void OnUpdate(ref SystemState state)
		{
			foreach (EnabledRefRW<AttackStartedEvent> attackStartedEvent in SystemAPI.Query<EnabledRefRW<AttackStartedEvent>>())
				attackStartedEvent.ValueRW = false;

			foreach (EnabledRefRW<AttackExecutedEvent> attackExecutedEvent in SystemAPI.Query<EnabledRefRW<AttackExecutedEvent>>())
				attackExecutedEvent.ValueRW = false;
		}
	}
}
