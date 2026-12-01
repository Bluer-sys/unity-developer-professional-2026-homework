using Modules.AudioEvents;
using Unity.Entities;
using Unity.Transforms;

namespace Game
{
	[UpdateInGroup(typeof(PresentationSystemGroup))]
	public partial struct AttackSfxSystem : ISystem
	{
		private const float AttackThreshold = 0.1f;

		public void OnUpdate(ref SystemState state)
		{
			state.Dependency.Complete();

			AudioSystem audioSystem = AudioSystem.Instance;

			if (audioSystem == null)
				return;

			foreach ((RefRO<AttackSfx> sfx, RefRO<LocalTransform> transform)
					 in SystemAPI.Query<RefRO<AttackSfx>, RefRO<LocalTransform>>()
						 .WithAll<AttackExecutedEvent>())
				audioSystem.PlayEvent(sfx.ValueRO.value,
					transform.ValueRO.Position,
					transform.ValueRO.Rotation,
					AttackThreshold);
		}
	}
}
