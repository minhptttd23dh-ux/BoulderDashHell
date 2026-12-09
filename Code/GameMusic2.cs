using Godot;
using System;

namespace BoulderDash {
public partial class GameMusic2 : HSlider
{
public string BusName { get; set; } = "Master";

private int _busIndex;

public override void _Ready() {
	_busIndex = AudioServer.GetBusIndex(BusName);
	
	float currentDb = AudioServer.GetBusVolumeDb(_busIndex);
	Value = Mathf.DbToLinear(currentDb);
	
	ValueChanged += OnVolumeChanged;
}

private void OnVolumeChanged(double value){
	float db = Mathf.LinearToDb((float)value);
	AudioServer.SetBusVolumeDb(_busIndex, db);
	
	AudioServer.SetBusMute(_busIndex, value <= 0.001);
}
}

}
