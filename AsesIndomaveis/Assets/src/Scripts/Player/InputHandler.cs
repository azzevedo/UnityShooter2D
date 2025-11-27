using UnityEngine;

namespace AsesIndomaveis
{
	public abstract class InputHandler : MonoBehaviour
	{
		public abstract float GetVerticalAxis();
		public abstract float GetHorizontalAxis();
		public abstract bool IsFireButtonPressed();
	}
}