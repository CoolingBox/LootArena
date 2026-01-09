using Godot;
using TinyFramework;

public partial class SettingPanel:BasePanel
{
	public override void OnShow()
	{
		base.OnShow();
		
		_TBGMBar.Value = SettingManager.Data.BGMVolume;
		_TSFXBar.Value = SettingManager.Data.SFXVolume;
		
		_TSaveButton.Pressed += OnSaveButtonPressed;
		_TBGMSlider.ValueChanged += OnBGMSliderValueChanged;
		_TSFXSlider.ValueChanged += OnSFXSliderValueChanged;
		
		_TestButton.Pressed += OnTestButtonPressed;
	}

	private void OnSFXSliderValueChanged(double value)
	{
		AudioManager.SetSFXVolume((float)value);
		_TSFXBar.Value = value;
		SettingManager.Data.SFXVolume = (float)value;
		
	}

	private void OnTestButtonPressed()
	{
		AudioManager.PlaySFX("Gunshot.wav",true);
	}

	private void OnBGMSliderValueChanged(double value)
	{
		AudioManager.SetBGMVolume((float)value);
		_TBGMBar.Value = value;
		SettingManager.Data.BGMVolume = (float)value;
	}


	private void OnSaveButtonPressed()
	{
		SaveManager.Save(SettingManager.Data);
		UIManager.HidePanel<SettingPanel>();
	}

	public override void OnHide()
	{
		base.OnHide();
		_TSaveButton.Pressed -= OnSaveButtonPressed;
		_TBGMSlider.ValueChanged -= OnBGMSliderValueChanged;
		_TSFXSlider.ValueChanged -= OnSFXSliderValueChanged;
		_TestButton.Pressed -= OnTestButtonPressed;
	}

}
