using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Bhaptics.SDK2;
using UnityEngine;

[Serializable]
public struct Motor
{
  public int position;
  public float intensity;
}

public class BhapticsCustomController : MonoBehaviour
{
  public PositionType positionType;
  [Range(0, 10)]
  public List<int> devices;
  
  
  private void Start()
  {
    
    switch (positionType)
    {
      case PositionType.Vest: for(int i = 0;i<32;i++)devices.Add(0); break;
      case PositionType.ForearmL: for(int i = 0;i<3;i++)devices.Add(0); break;
      case PositionType.ForearmR: for(int i = 0;i<3;i++)devices.Add(0); break;
      case PositionType.Head: for(int i = 0;i<4;i++)devices.Add(0); break;
      case PositionType.HandL: for(int i = 0;i<3;i++)devices.Add(0); break;
      case PositionType.HandR: for(int i = 0;i<3;i++)devices.Add(0); break;
      case PositionType.FootL: for(int i = 0;i<3;i++)devices.Add(0); break;
      case PositionType.FootR: for(int i = 0;i<3;i++)devices.Add(0); break;
      case PositionType.GloveL: for(int i = 0;i<6;i++)devices.Add(0); break;
      case PositionType.GloveR: for(int i = 0;i<6;i++)devices.Add(0); break;
    }
  }
  
  private void Update()
  {
    PlayHaptic();
  }

  private void PlayHaptic()
  {
    BhapticsLibrary.PlayMotors((int)positionType, devices.ToArray(),300); 
  }
  
}
