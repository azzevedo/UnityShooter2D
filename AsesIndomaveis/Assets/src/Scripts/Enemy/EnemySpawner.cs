using System.Collections;
using NaughtyAttributes;
using UnityEngine;

namespace AsesIndomaveis
{
	public class EnemySpawner : MonoBehaviour
	{
		private static WaitForSeconds s_waitForSeconds;

		[Required, SerializeField]
		BoxCollider2D m_boxCollider;

		[Required, SerializeField]
		GameObject m_enemyPool; // TODO

		[SerializeField]
		float m_spawnFrequency = 1.5f;

		// Ponto mínimo e máximo em X para randomizar o Spawn
		float m_minX, m_maxX;

		void Start()
		{
			m_minX = m_boxCollider.bounds.min.x;
			m_maxX = m_boxCollider.bounds.max.x;

			s_waitForSeconds = new(m_spawnFrequency);

			StartCoroutine(Spawn());
		}

		IEnumerator Spawn()
		{
			var randomX = GetRandomXPoint();

			// TODO lançar num ponto em X
			// enemyPool

			yield return s_waitForSeconds;
		}

		float GetRandomXPoint()
		{
			return Random.Range(m_minX, m_maxX);
		}
	}
}