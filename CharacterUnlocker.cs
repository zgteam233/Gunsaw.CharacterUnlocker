using System.Collections.Generic;
using BepInEx.Logging;
using UnityEngine;

namespace Gunsaw.CharacterUnlocker;

public sealed class CharacterUnlocker
{
    private readonly ManualLogSource _logger;

    public CharacterUnlocker(ManualLogSource logger)
    {
        _logger = logger;
    }

    public HashSet<int> DiscoverCharacterIndices()
    {
        HashSet<int> indices = new HashSet<int>();

        BodyScript[] bodies = Object.FindObjectsOfType<BodyScript>();

        foreach (BodyScript body in bodies)
        {
            if (body == null)
                continue;

            int index = body.swapUnlockIndex;

            indices.Add(index);

            _logger.LogInfo(
                $"Found BodyScript: {body.name}, index: {index}"
            );
        }

        _logger.LogInfo(
            $"Discovered {indices.Count} unique character indices."
        );

        return indices;
    }
}