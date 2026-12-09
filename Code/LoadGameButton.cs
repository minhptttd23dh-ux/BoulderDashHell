using Godot;
using System;

namespace BoulderDash {

public partial class LoadGameButton : Button
{
	[Export] PackedScene sceneToSwitchTo;
	
	public override void _Ready() {
		
		Pressed += OnSwitchSceneButtonPressed;
	}
	
	private void OnSwitchSceneButtonPressed() {
		
		if(GetParent().GetParent() is MenuTab menuTab){
			menuTab.LoadSceneRequest(sceneToSwitchTo);
		}
	}
	
}


}
