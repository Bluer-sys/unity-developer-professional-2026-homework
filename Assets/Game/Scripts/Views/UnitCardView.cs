using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
	public sealed class UnitCardView : MonoBehaviour
	{
		public event Action OnClicked;

		[SerializeField] private TMP_Text _progress;
		[SerializeField] private ProgressBarPro _progressBar;
		[SerializeField] private Button _button;

		public void SetVisible(bool isVisible)
		{
			if (gameObject.activeSelf != isVisible)
				gameObject.SetActive(isVisible);
		}

		public void SetProgress(string caption, float progress)
		{
			_progress.text = caption;
			_progressBar.SetValue(progress);
		}

		public void SetInteractable(bool interactable)
		{
			_button.interactable = interactable;
		}

		private void OnEnable()
		{
			_button.onClick.AddListener(HandleClick);
		}

		private void OnDisable()
		{
			_button.onClick.RemoveListener(HandleClick);
		}

		private void HandleClick()
		{
			if (_button.IsInteractable())
				OnClicked?.Invoke();
		}
	}
}
