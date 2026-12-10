///--------------------------------------------///
///-----MADE WITH: UNODE VISUAL SCRIPTING-----///
///------------------------------------------///
#pragma warning disable
using UnityEngine;
using System.Collections.Generic;

namespace TestesUnode {
	public class MyGraph : MaxyGames.UNode.RuntimeBehaviour {	
		public float zAngle = 0.1F;
		
		private void Start() {
		}
		
		private void Update() {
			this.transform.Rotate(0F, 0F, zAngle);
		}
	}

}
