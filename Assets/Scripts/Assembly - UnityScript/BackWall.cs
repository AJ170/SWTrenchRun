using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class BackWall : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class OnTriggerEnter_0024353 : GenericGenerator<WaitForSeconds>
	{
		internal Collider _0024other1335;

		internal BackWall _0024self_1336;

		public OnTriggerEnter_0024353(Collider other, BackWall self_)
		{
			_0024other1335 = other;
			_0024self_1336 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024other1335, _0024self_1336);
		}
	}

	public static bool hitBackWall = false;

	private GameObject explosionLarge;

	private bool canCollide;

	public BackWall()
	{
		canCollide = true;
	}

	public IEnumerator OnTriggerEnter(Collider other)
	{
		return new OnTriggerEnter_0024353(other, this).GetEnumerator();
	}

	public void Main()
	{
	}
}
