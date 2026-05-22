using System.Collections.Generic;
using UnityEngine;
using UnityServer.Devices;

public class UnityTouchManager : MonoBehaviour, ITouchManager
{
	protected Dictionary<int, TouchState> phases = new Dictionary<int, TouchState>();

	protected TouchState[] m_touches;

	protected bool _isDirty = true;

	private static object phaseLocker = new object();

	public TouchState[] touches
	{
		get
		{
			lock (phaseLocker)
			{
				TouchState[] array = new TouchState[phases.Count];
				phases.Values.CopyTo(array, 0);
				return array;
				IL_0036:
				TouchState[] result;
				return result;
			}
		}
		set
		{
			lock (phaseLocker)
			{
				int num = 0;
				int num2 = value.Length;
				for (int i = 0; i < num2; i++)
				{
					TouchState touchState = value[i];
					if (!phases.ContainsKey(touchState.touchID))
					{
						num++;
					}
					phases[touchState.touchID] = touchState;
				}
				if (phases.Count > value.Length)
				{
					Dictionary<int, TouchState>.ValueCollection.Enumerator enumerator = phases.Values.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							TouchState current = enumerator.Current;
							bool flag = false;
							int num3 = value.Length;
							for (int j = 0; j < num3; j++)
							{
								TouchState touchState2 = value[j];
								if (current == touchState2)
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								current.setPhase(4);
							}
						}
					}
					finally
					{
						enumerator.Dispose();
					}
				}
			}
		}
	}

	public void Start()
	{
	}

	public void Update()
	{
	}

	public void LateUpdate()
	{
		reset();
	}

	protected void resetTouchPhases()
	{
		lock (phaseLocker)
		{
			int[] array = new int[phases.Count];
			phases.Keys.CopyTo(array, 0);
			int[] array2 = array;
			int num = array2.Length;
			for (int i = 0; i < num; i++)
			{
				int key = array2[i];
				if (phases[key].phase != UnityServer.Devices.TouchPhase.Moved && phases[key].phase != UnityServer.Devices.TouchPhase.Began && phases[key].phase != UnityServer.Devices.TouchPhase.Stationary)
				{
					phases.Remove(key);
				}
			}
		}
	}

	public void reset()
	{
		resetTouchPhases();
	}
}
