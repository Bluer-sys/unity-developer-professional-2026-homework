using TMPro;
using UnityEngine;

namespace Game
{
	public sealed class HealthView : MonoBehaviour
	{
		[field: SerializeField] public TeamType Team { get; private set; }
		[SerializeField] private TMP_Text _healthValue;
		[SerializeField] private ProgressBarPro _healthProgressBar;

		public void SetHealth(int health, int maxHealth)
		{
			_healthValue.text = $"{health}/{maxHealth}";
			_healthProgressBar.SetValue(health, maxHealth);
		}
	}
}
