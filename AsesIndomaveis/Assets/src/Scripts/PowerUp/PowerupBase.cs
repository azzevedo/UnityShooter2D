using UnityEngine;

namespace AsesIndomaveis.PowerUp
{
	public abstract class PowerupBase : MonoBehaviour, IReturnable
	{
		[SerializeField] float m_speed = 1;

		public void ReturnToPool()
		{
			print($"//TODO Retornando PowerUp ao pool");
		}
	}
}