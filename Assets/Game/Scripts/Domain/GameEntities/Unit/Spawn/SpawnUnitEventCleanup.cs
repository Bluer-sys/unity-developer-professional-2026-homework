using Unity.Burst;
using Unity.Entities;

namespace Game
{
	[BurstCompile, UpdateInGroup(typeof(CleanupSystemGroup))]
	public partial struct SpawnUnitEventCleanup : ISystem
	{
		[BurstCompile]
		public void OnUpdate(ref SystemState state)
		{
			foreach (EnabledRefRW<SpawnUnitEvent> spawnUnitEvent in SystemAPI.Query<EnabledRefRW<SpawnUnitEvent>>())
				spawnUnitEvent.ValueRW = false;
		}
	}
}
