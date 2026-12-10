namespace AsesIndomaveis.Enemy
{
	public class Vogon : EnemyBase
	{
		public override void ReturnToPool()
		{
			base.ReturnToPool();
			print(nameof(Vogon));
		}
	}
}