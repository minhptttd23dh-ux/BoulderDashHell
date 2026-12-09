using Godot;
using System;

namespace BoulderDash {


// Code for loading the game when the start game button is pressed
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
