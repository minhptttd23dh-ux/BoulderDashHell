using Godot;
using System;

namespace BoulderDash {

// Creating the slider variable so that the audio can be changed

public partial class MenuMusic : HSlider
{
public string BusName { get; set; } = "Game";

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
