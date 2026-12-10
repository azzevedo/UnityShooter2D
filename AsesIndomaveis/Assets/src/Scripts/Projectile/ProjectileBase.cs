using UnityEngine;

namespace AsesIndomaveis.Projectile
{
	public abstract class ProjectileBase : MonoBehaviour, IReturnable
	{
		public void ReturnToPool()
		{
			print("// TODO Retornando protétil ao Pool");
		}
	}
}