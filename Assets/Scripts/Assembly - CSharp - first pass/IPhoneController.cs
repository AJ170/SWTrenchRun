using UnityEngine;
using UnityServer.Devices;

public class IPhoneController : IXWingController
{
	public UnityServer.Devices.iPhone iphone;

	public IPhoneController(UnityServer.Devices.iPhone iphone)
	{
		this.iphone = iphone;
	}

	public Vector3 GetAcceleration()
	{
		if (iphone != null)
		{
			return iphone.acceleration;
		}
		return Vector3.zero;
	}

	public void Dispose()
	{
	}
}
