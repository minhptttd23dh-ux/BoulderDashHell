using Godot;
using System;

namespace BoulderDash {


// Code for the visibility of menus when manipulating them
public partial class MenuTab : PanelContainer
{
	private MainMenuSettings mainMenu;
	
	public override void _Ready() {
		if(GetParent() is MainMenuSettings) {
			mainMenu = GetParent() as MainMenuSettings;
		}
	}
	
	public void OnMenuSwapButtonPressed(int swapIndex) {
		mainMenu.SwapMenu(swapIndex, GetIndex());
		Visible = false;
	}
	
	public void OnMenuReturnButtonPressed() {
		mainMenu.SwapMenuBack();
		Visible = false;
	}
	
	public void LoadSceneRequest(PackedScene loadscene) {
		mainMenu.OnSwapScene(loadscene);
	}
}

}
