using UnityEngine;

namespace Game
{
	[DisallowMultipleComponent, RequireComponent(typeof(CombatUnitAuthoring))]
	public abstract class AttackAuthoring : MonoBehaviour {}
}
