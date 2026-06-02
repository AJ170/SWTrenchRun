using UnityEngine;

[AddComponentMenu("Detonator/Object Spray")]
[RequireComponent(typeof(Detonator))]
public class DetonatorSpray : DetonatorComponent
{
	public GameObject sprayObject;

	public int count = 10;

	public float startingRadius;

	public float velocity = 15f;

	public float minScale = 1f;

	public float maxScale = 1f;

	private bool _delayedExplosionStarted;

	private float _explodeDelay;

	private Vector3 _explosionPosition;

	private float _tmpScale;

	public override void Init()
	{
	}

	private void Update()
	{
		if (_delayedExplosionStarted)
		{
			_explodeDelay -= Time.deltaTime;
			if (_explodeDelay <= 0f)
			{
				Explode();
			}
		}
	}

	public override void Explode()
	{
		if (!_delayedExplosionStarted)
		{
			_explodeDelay = explodeDelayMin + Random.value * (explodeDelayMax - explodeDelayMin);
		}
		if (_explodeDelay <= 0f)
		{
			int num = (int)(detail * (float)count);
			for (int i = 0; i < num; i++)
			{
				Vector3 b = Random.onUnitSphere * (startingRadius * size);
				Vector3 b2 = new Vector3(velocity * size, velocity * size, velocity * size);
				GameObject gameObject = Object.Instantiate(sprayObject, base.transform.position + b, base.transform.rotation) as GameObject;
				gameObject.transform.parent = base.transform;
				_tmpScale = minScale + Random.value * (maxScale - minScale);
				_tmpScale *= size;
				Vector3 vector2 = gameObject.transform.localScale = new Vector3(_tmpScale, _tmpScale, _tmpScale);
				gameObject.GetComponent<Rigidbody>().velocity = Vector3.Scale(b.normalized, b2);
				UnityEngine.Object.Destroy(gameObject, duration * timeScale);
				_delayedExplosionStarted = false;
				_explodeDelay = 0f;
			}
		}
		else
		{
			_delayedExplosionStarted = true;
		}
	}

	public void Reset()
	{
	}
}
