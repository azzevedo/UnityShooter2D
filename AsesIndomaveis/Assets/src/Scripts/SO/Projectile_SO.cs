using AsesIndomaveis.Enum;
using UnityEngine;

namespace AsesIndomaveis
{
	[CreateAssetMenu(menuName = "Configs/Projectile_SO", fileName = "Projectile_SO")]
	public class Projectile_SO : ScriptableObject
	{
		public Sprite Sprite;
		public ProjectileType ProjectileType;
	}
}