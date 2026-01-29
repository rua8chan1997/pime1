using System;

namespace MapTool.Core
{
    public enum LayerFilterMode
    {
        Default,
        All,
        Layer
    }

    public readonly struct LayerFilterState : IEquatable<LayerFilterState>
    {
        public LayerFilterMode Mode { get; }
        public int LayerIndex { get; }

        public LayerFilterState(LayerFilterMode mode, int layerIndex = 0)
        {
            Mode = mode;
            LayerIndex = layerIndex;
        }

        public static LayerFilterState Default => new LayerFilterState(LayerFilterMode.Default);

        public override bool Equals(object obj)
        {
            return obj is LayerFilterState other && Equals(other);
        }

        public bool Equals(LayerFilterState other)
        {
            return Mode == other.Mode && LayerIndex == other.LayerIndex;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return ((int)Mode * 397) ^ LayerIndex;
            }
        }

        public static bool operator ==(LayerFilterState left, LayerFilterState right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(LayerFilterState left, LayerFilterState right)
        {
            return !(left == right);
        }
    }
}

