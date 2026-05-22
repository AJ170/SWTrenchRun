using System;
using UnityEngine;

[Serializable]
public class TowerCannons : MonoBehaviour
{
	public ParticleEmitter emitter;

	public void Start()
	{
		emitter.emit = true;
	}

	public void Main()
	{
	}
}
