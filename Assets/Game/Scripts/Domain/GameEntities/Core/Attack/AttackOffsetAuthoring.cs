using Unity.Entities;
using UnityEngine;

namespace Game
{
	public sealed class AttackOffsetAuthoring : MonoBehaviour
	{
		[SerializeField]
		private Transform _attackPoint;

		private sealed class Baker : Baker<AttackOffsetAuthoring>
		{
			public override void Bake(AttackOffsetAuthoring authoring)
			{
				Entity entity = GetEntity(TransformUsageFlags.None);

				AddComponent(entity, new AttackOffset
				{
					value = authoring._attackPoint.position - authoring.transform.position
				});
			}
		}
	}
}
