using UnityEngine;

namespace AsesIndomaveis
{
	public class PlayerController : MonoBehaviour, ITakeDamage
	{
		[SerializeField] int m_life = 1;
		public void TakeDamage(int amount)
		{
			m_life -= amount;
			if (m_life <= 0)
			{
				/* TODO
				Partículas, desativar GameObject
				Mudar de cena (unload)
				*/
				print($"Player is no more");
			}
		}
	}
}