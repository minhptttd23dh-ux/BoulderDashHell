using Godot;
using System;

namespace BoulderDash {


// Code for the menu switch button
public partial class StartButton : Button
{
	[Export] Node SwitchToMenu;
	
	public override void _Ready() {
		Pressed += OnBitchButtonPressed;
	}
		
	private void OnBitchButtonPressed() {
		if(GetParent().GetParent() is MenuTab menuTab){
			menuTab.OnMenuSwapButtonPressed(SwitchToMenu.GetIndex());
		}
	}
}

}
