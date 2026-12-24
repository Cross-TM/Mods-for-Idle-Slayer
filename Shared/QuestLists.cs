using Il2Cpp;
using QuestList = Il2CppSystem.Collections.Generic.List<Il2Cpp.Quest>;

namespace SharedCode;

internal static class QuestLists
{
    /// <summary>
    /// The unclaimed quests of every section, replacing QuestsList.lastScrollListData, which the game no longer has.
    /// Returns null while the game has not filled its lists yet, so callers don't mistake that for "no quests left".
    /// </summary>
    public static QuestList GetUnclaimedQuests(this QuestsList questsList)
    {
        var unclaimed = new QuestList();
        bool filled = false;

        void Append(QuestList section)
        {
            if (section == null) return;

            foreach (var quest in section)
            {
                if (quest == null) continue;
                filled = true;
                if (!quest.isClaimed) unclaimed.Add(quest);
            }
        }

        Append(questsList.eventQuests);
        Append(questsList.weeklyQuests);
        Append(questsList.dailyQuests);
        Append(questsList.mainQuests);

        if (questsList.collabQuests != null)
        {
            foreach (var collab in questsList.collabQuests)
                Append(collab.Value);
        }

        return filled ? unclaimed : null;
    }
}
