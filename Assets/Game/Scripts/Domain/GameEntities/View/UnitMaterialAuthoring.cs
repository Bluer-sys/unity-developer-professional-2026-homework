using Unity.Entities;
using UnityEngine;

namespace Game
{
	[DisallowMultipleComponent]
	public sealed class UnitMaterialAuthoring : MonoBehaviour
	{
		[SerializeField] private TeamViewConfig _teamViewConfig;

		private sealed class Baker : Baker<UnitMaterialAuthoring>
		{
			public override void Bake(UnitMaterialAuthoring authoring)
			{
				DependsOn(authoring._teamViewConfig);
				if (authoring._teamViewConfig == null)
					return;

				Entity entity = GetEntity(TransformUsageFlags.Dynamic);
				AddComponent(entity, new UnitMaterialBakingData
				{
					blue = authoring._teamViewConfig.GetTeam(TeamType.Blue).Material,
					red = authoring._teamViewConfig.GetTeam(TeamType.Red).Material
				});
				AddBuffer<UnitEquipment>(entity);
			}
		}
	}
}
