using System.Net;
using UnityEngine;

public class LoopAddress : MonoBehaviour
{
	private string output = "";

	private void Start()
	{
		InvokeRepeating("eLoop", 0f, 0.5f);
	}

	private void OnGUI()
	{
		Rect position = new Rect(0f, 0f, 400f, 600f);
		GUI.Label(position, output);
	}

	private void eLoop()
	{
		IPHostEntry hostEntry = Dns.GetHostEntry(Dns.GetHostName());
		IPAddress[] addressList = hostEntry.AddressList;
		output += Dns.GetHostName() + "\n";
		IPAddress[] array = addressList;
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			IPAddress iPAddress = array[i];
			output += iPAddress.ToString() + "\n";
		}
		output += "--------------\n";
	}
}
