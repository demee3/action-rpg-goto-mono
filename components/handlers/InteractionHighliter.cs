using Godot;

public class InteractionHighlighter
{
    private MeshInstance3D _mesh;
    private ShaderMaterial _uniqueMat;
    private Tween _tween;
    private Color _activeColor = new Color(0.46f, 0.46f, 1.0f, 1.0f);
    private Color _baseColor = new Color(0, 0, 0, 1);

    public InteractionHighlighter(MeshInstance3D mesh)
    {
        _mesh = mesh;
        SetupMaterial();
    }

    private void SetupMaterial()
    {
        if (_mesh == null) return;
        Material baseMat = _mesh.GetActiveMaterial(0);
        if (baseMat == null) return;

        Material matCopy = (Material)baseMat.Duplicate();
        _mesh.MaterialOverride = matCopy;

        if (matCopy is ShaderMaterial sh) _uniqueMat = sh;
        else if (matCopy.NextPass is ShaderMaterial npsh) _uniqueMat = npsh;
    }

    public void SetHighlight(bool enabled)
    {
        if (_uniqueMat == null) return;
        _tween?.Kill();
        _tween = _mesh.CreateTween();

        Color target = enabled ? _activeColor : _baseColor;
        _tween.TweenProperty(_uniqueMat, "shader_parameter/outline_color", target, 0.3f);
    }
}