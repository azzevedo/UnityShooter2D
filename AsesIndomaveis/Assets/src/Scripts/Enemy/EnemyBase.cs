using UnityEngine;


namespace AsesIndomaveis.Enemy
{
	public abstract class EnemyBase : MonoBehaviour, IReturnable, ITakeDamage
	{
		[SerializeField] protected int m_life = 1;
		[SerializeField] protected float m_speed = 1;

		public virtual void ReturnToPool()
		{
			print($"//TODO Retornando Enemy ao pool");
		}

		public virtual void TakeDamage(int amount)
		{
			m_life -= amount;
			if (m_life <= 0)
			{
				/* TODO
				Animação/Partículas, desativar GameObject*/
				print("Se escafedeu!");
			}
		}
	}
}