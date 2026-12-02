using SnivelerCode.GpuAnimation.Runtime.Authoring;
using Unity.Entities;

namespace Game
{
	public sealed class UnitAnimationBaker : Baker<AnimatorAuthoring>
	{
		public override void Bake(AnimatorAuthoring authoring)
		{
			CombatUnitAuthoring unit = GetComponentInParent<CombatUnitAuthoring>();
			if (unit == null)
				return;

			AddComponent(GetEntity(TransformUsageFlags.Dynamic), new UnitAnimation
			{
				unit = GetEntity(unit, TransformUsageFlags.None),
				isMoving = GetParameter(authoring, "IsMoving"),
				attack = GetParameter(authoring, "Fire"),
				takeDamage = GetParameter(authoring, "TakeDamage"),
				death = GetParameter(authoring, "Death")
			});
		}

		private static byte GetParameter(AnimatorAuthoring authoring, string name)
		{
			return (byte)authoring.Parameters.FindIndex(parameter => parameter.Name == name);
		}
	}
}
