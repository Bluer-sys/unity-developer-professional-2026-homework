using Modules.AudioEvents;
using Unity.Entities;
using UnityEngine;

namespace Game
{
	public sealed class AttackSfxAuthoring : MonoBehaviour
	{
		[SerializeField]
		private AudioEventSerialized _value;

		private sealed class Baker : Baker<AttackSfxAuthoring>
		{
			public override void Bake(AttackSfxAuthoring authoring)
			{
				Entity entity = GetEntity(TransformUsageFlags.Dynamic);
				AddComponent(entity, new AttackSfx { value = authoring._value });
			}
		}
	}
}
