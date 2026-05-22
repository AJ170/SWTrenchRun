using System;
using UnityEngine;

[Serializable]
public class TrenchContainer : MonoBehaviour
{
	public bool isLastInLevel;

	public int previousState;

	public int assignedState;

	public CannonContainer currentCannonContainer;

	public ObstacleContainer currentObstacleContainer;

	public TrenchContainer()
	{
		isLastInLevel = false;
		previousState = TrenchContainerSettings.UNASSIGNED;
		assignedState = TrenchContainerSettings.UNASSIGNED;
	}

	public void Main()
	{
	}
}
