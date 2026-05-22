using System;
using UnityEngine;

[Serializable]
public class TiePilot : MonoBehaviour
{
	public AudioSource thump;

	public void Update()
	{
		transform.Rotate(1f, -1f, -1f);
	}

	public void OnTriggerEnter(Collider other)
	{
		checked
		{
			if (other.gameObject.name.ToLower().IndexOf("xwing") > -1)
			{
				thump.PlayOneShot(thump.clip);
				ScoreManager.currentScore += 5000;
				UnityEngine.Debug.Log("--------------------------------- HELMET COLLISION-----------------------------");
			}
		}
	}

	public void OnCollisionEnter(Collision collision)
	{
	}

	public void Main()
	{
	}
}
