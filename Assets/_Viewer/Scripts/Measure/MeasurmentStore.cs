using System.Collections.Generic;

namespace Viewer.Measure
{
    /// <summary>Finished measurements. Lives outside MeasureTool so closing the tool keeps them.</summary>
    public sealed class MeasurementStore
    {
        private readonly List<Measurement> _items = new List<Measurement>();

        public IReadOnlyList<Measurement> Items => _items;

        public void Add(Measurement measurement) => _items.Add(measurement);
    }
}