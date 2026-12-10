using AsesIndomaveis.Pools;
using AsesIndomaveis.Projectile;
using UnityEngine;

namespace AsesIndomaveis
{
	public class Weapon : MonoBehaviour
	{
		/*
		TODO deve ter um pool com Projéteis
		Mas qual o projétil da vez???

		// [SerializeField] ProjectilePool _projectilePool;

		Ter vários pools para cada tipo de projétil
		Criar um ProjectileType (enum) e adicionar ao Pool relativo

		Exemplo: se o player pegar um PowerUp de arma, mudar seu tipo de tiro
		(Definido no Pool)


		// [SerializeField] ProjectileBase _projectile;
		*/


		public void Shoot()
		{
			// TODO adicionar o projétil à cena
			print("FIRE");
		}
	}
}