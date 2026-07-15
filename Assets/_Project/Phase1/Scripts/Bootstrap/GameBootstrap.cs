using UnityEngine;

namespace Level1.Phase1
{
    /// <summary>
    /// Composition root (manual DI). News up the concrete input + text source and
    /// injects them, plus the scene's boxes, into the GridController. This is the
    /// only place that knows the concretes — everything else depends on abstractions.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] GridController _grid;
        [SerializeField] Box[] _boxes;
        [SerializeField] string _csvFileName = "TextData.csv";

        void Awake()
        {
            ITextProvider text = CsvTextProvider.FromStreamingAssets(_csvFileName);
            IFocusInput input = new UnityFocusInput();
            _grid.Construct(input, text, _boxes); // Box[] → IReadOnlyList<IBox> via covariance
        }
    }
}
