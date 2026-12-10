using System.Collections;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace AsesIndomaveis
{
	public class Shooter : MonoBehaviour
	{
		private static WaitForSeconds _cooldownFeedbackWaitForSeconds = new (.01f);
		[Required]
		[SerializeField] PlayerMovement _playerMovement;

		private static WaitForSeconds _cooldown;

		[SerializeField] float _fireRate = 1f;
		[SerializeField] Weapon[] _weapons;

		Coroutine _currentCoroutine;

		[SerializeField] Image _cooldownFeedback; 

		void Start()
		{
			_cooldown = new(_fireRate);
		}

		void Update()
		{
			if (_playerMovement.InputHandler.IsFireButtonPressed())
			{
				Shoot();
			}
		}

		private void Shoot()
		{
			if (_currentCoroutine is not null) return;

			_currentCoroutine = StartCoroutine(ShootCoroutine());
			StartCoroutine(DebugTimer());
		}

		IEnumerator ShootCoroutine()
		{
			foreach(Weapon w in _weapons)
			{
				w.Shoot();
			}

			yield return _cooldown;

			yield return _currentCoroutine = null;
		}

		IEnumerator DebugTimer()
		{
			float cooldown = _fireRate;
			float decrementTime = 0.01f;

			while (cooldown > 0)
			{
				cooldown -= decrementTime;
				_cooldownFeedback.fillAmount = Mathf.Clamp(cooldown, 0, 1);
				yield return _cooldownFeedbackWaitForSeconds;
			}

			_cooldownFeedback.fillAmount = 1f;
		}
	}
}