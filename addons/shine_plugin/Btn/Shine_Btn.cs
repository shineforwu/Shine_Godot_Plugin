/*
 * @Author: Shine__Wu 
 * @Date: 2026-07-31 13:34:10 
 * @Last Modified by: Shine__Wu
 * @Last Modified time: 2026-07-31 15:07:56
 */
using Godot;
using System;
[Tool]
[GlobalClass]
/// <summary>
/// Shine 按钮插件 / Shine Button Plugin
/// </summary>
public partial class Shine_Btn : Button
{
	Shine_Btn()
	{
		this.MouseEntered += Shake;
		this.FocusEntered += Shake;
	}
	~Shine_Btn()
	{
		this.MouseEntered -= Shake;
		this.FocusEntered -= Shake;
	}
	#region Member variable / 成员变量
	#region 导出属性 [Export] / Export Properties [Export]
	/// <summary>
	/// 是否使用主题 / Whether to use theme
	/// <value>
	/// true: 使用主题 / Use theme
	/// false: 不使用主题 / Don't use theme
	/// </value>
	/// </summary>
	[Export] public bool Is_Used_Theme = true;
	/// <summary>
	/// 按钮精灵 / Button sprite
	/// </summary>
	[Export] public Sprite2D Btn_Sprite = null;
	/// <summary>
	/// 按钮主题 / Button theme
	/// </summary>
	[Export] public Theme theme = null;
	/// <summary>
	/// 是否使用震动 / Whether to use shake effect
	/// </summary>
	[Export] public bool Is_Used_Shake = true;
	#endregion 导出属性 [Export] / Export Properties [Export]
	private string themePath = "res://addons/shine_plugin/Btn/Theme/Empty_Btn.tres";
	#endregion Member variable
	#region Methods
	#region Godot 自带方法 / Godot Built-in Methods
	public override void _Ready()
	{
		if (theme == null)
		{
			theme = GD.Load<Theme>(themePath);
		}
		if (Is_Used_Theme)
		{
			this.Theme = theme;
		}
		else
		{
			this.Theme = null;
		}
	}

	public override void _EnterTree()
	{
		if (Btn_Sprite != null)
		{
			Btn_Sprite.GlobalPosition = GlobalPosition + this.Size / 2f;
		}
		if (Is_Used_Shake)
		{
			this.PivotOffset = this.Size / 2f;
		}
	}

	public override void _ExitTree()
	{
	}
	#endregion Godot 自带方法 / Godot Built-in Methods
	#region 自定义方法 / Custom Methods
	/// <summary>
	/// 按钮震动 / Button shake effect
	/// </summary>
	public virtual void Shake()
	{
		if (!Is_Used_Shake)
		{
			return;
		}
		Tween tween = CreateTween();
		for (int i = 0; i < 5; i++)
		{
			tween.TweenProperty(this, "rotation", Math.PI / 12, 0.1f);
			tween.TweenProperty(this, "rotation", -Math.PI / 12, 0.1f);

		}
		tween.TweenCallback(
			Callable.From(() =>
			{
				this.Rotation = 0;
			})
		);
	}
	#endregion 自定义方法 / Custom Methods
	#endregion Methods
}