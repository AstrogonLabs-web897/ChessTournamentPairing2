using System;
using System.Collections.Generic;
using System.Linq;
namespace ChessTournamentPairing2
{
    public class PairingEngine
    {
        public List<Matchup> GeneratePairings(List<Player> players, string system, string roundMode, int currentRound, out string warningMessage)
        {
            warningMessage = string.Empty;
            var pairings = new List<Matchup>();

            if (system == "Швейцарская система")
            {
                RunSwissPairing(players, roundMode, currentRound, pairings, out warningMessage);
            }
            else if (system == "Круговая система (Round-robin)")
            {
                RunRoundRobinPairing(players, currentRound, pairings, out warningMessage);
            }

            return pairings;
        }

        public void SimulateResults(List<Player> players, List<Matchup> pairings)
        {
            Random rand = new Random();
            foreach (var match in pairings)
            {
                if (match.IsByeMatch)
                {
                    match.White.Points += 1.0;
                    match.White.ReceivedBye = true;
                }
                else
                {
                    match.White.PlayedAgainstIds.Add(match.Black.Id);
                    match.Black.PlayedAgainstIds.Add(match.White.Id);
                    int outcome = rand.Next(3);
                    if (outcome == 0) match.White.Points += 1.0;
                    else if (outcome == 1) { match.White.Points += 0.5; match.Black.Points += 0.5; }
                    else match.Black.Points += 1.0;
                }
            }
        }
        // Логика запуска Швейцарской системы
        public void RunSwissPairing(List<Player> players, string roundType, int currentRound, List<Matchup> pairings, out string warningMessage)
        {
            warningMessage = string.Empty;
            List<Player> pool = players.OrderByDescending(p => p.Points).ThenByDescending(p => p.Rating).ToList();

            if (pool.Count % 2 != 0)
            {
                Player? byePlayer = pool.AsEnumerable().Reverse().FirstOrDefault(p => !p.ReceivedBye);
                if (byePlayer != null)
                {
                    pairings.Add(new Matchup
                    {
                        White = byePlayer,
                        Black = new Player { Id = -1, Name = "ВЫХОДНОЙ (BYE)", Rating = 0 },
                        IsByeMatch = true
                    });
                    pool.Remove(byePlayer);
                }
            }

            if (roundType == "Жеребьевка 1-го тура")
            {
                int half = pool.Count / 2;
                for (int i = 0; i < half; i++)
                {
                    AssignColorsAndAddMatch(pool[i], pool[i + half], currentRound, pairings);
                }
            }
            else
            {
                if (!GenerateSwissRecursive(pool, currentRound, pairings))
                {
                    warningMessage = "Применен принудительный подбор пар.";
                    GenerateFallbackPairings(pool, currentRound, pairings);
                }
            }
        }
        // Логика запуска Круговой системы (Алгоритм Бергера / Карусель)
        public void RunRoundRobinPairing(List<Player> players, int currentRound, List<Matchup> pairings, out string warningMessage)
        {
            warningMessage = string.Empty;
            List<Player> pool = players.OrderBy(p => p.Id).ToList();

            if (pool.Count % 2 != 0)
                pool.Add(new Player { Id = -1, Name = "ВЫХОДНОЙ (BYE)", Rating = 0 });

            int numPlayers = pool.Count;
            if (currentRound > numPlayers - 1)
            {
                warningMessage = "Все туры кругового турнира уже сыграны!";
                return;
            }
            // Сдвиг пула игроков по кругу в зависимости от текущего тура (алгоритм карусели)
            int shift = currentRound - 1;
            for (int i = 0; i < numPlayers / 2; i++)
            {
                int home = (i == 0) ? numPlayers - 1 : (i + shift) % (numPlayers - 1);
                int away = (numPlayers - 1 - i + shift) % (numPlayers - 1);

                Player p1 = pool[home];
                Player p2 = pool[away];

                if (p1.Id == -1) pairings.Add(new Matchup { White = p2, Black = p1, IsByeMatch = true });
                else if (p2.Id == -1) pairings.Add(new Matchup { White = p1, Black = p2, IsByeMatch = true });
                else
                {   // В круговой системе цвет чередуется в зависимости от четности тура
                    if ((currentRound + i) % 2 == 0) pairings.Add(new Matchup { White = p1, Black = p2 });
                    else pairings.Add(new Matchup { White = p2, Black = p1 });
                }
            }
        }

        private bool GenerateSwissRecursive(List<Player> pool, int currentRound, List<Matchup> pairings)
        {
            if (pool.Count == 0) return true;
            Player first = pool[0];

            for (int i = 1; i < pool.Count; i++)
            {
                Player potentialOpponent = pool[i];
                if (!first.PlayedAgainstIds.Contains(potentialOpponent.Id))
                {
                    pool.RemoveAt(i);
                    pool.RemoveAt(0);

                    if (GenerateSwissRecursive(pool, currentRound, pairings))
                    {
                        AssignColorsAndAddMatch(first, potentialOpponent, currentRound, pairings);
                        return true;
                    }

                    pool.Insert(0, first);
                    pool.Insert(i, potentialOpponent);
                }
            }
            return false;
        }
        // Аварийный алгоритм (если жесткие правила ФИДЕ вошли в тупик на малом числе игроков)
        private void GenerateFallbackPairings(List<Player> pool, int currentRound, List<Matchup> pairings)
        {
            while (pool.Count >= 2)
            {
                Player first = pool[0];
                Player second = pool[1];
                pool.RemoveRange(0, 2);
                AssignColorsAndAddMatch(first, second, currentRound, pairings);
            }
        }
        // Интеллектуальное распределение цвета фигур на основе истории игрока
        private void AssignColorsAndAddMatch(Player p1, Player p2, int currentRound, List<Matchup> pairings)
        {
            if (p1.ColorBalance > p2.ColorBalance)
            {
                pairings.Add(new Matchup { White = p2, Black = p1 });
                p2.ColorBalance++; p1.ColorBalance--;
            }
            else if (p1.ColorBalance < p2.ColorBalance)
            {
                pairings.Add(new Matchup { White = p1, Black = p2 });
                p1.ColorBalance++; p2.ColorBalance--;
            }
            else
            {
                if (p1.Id % 2 == currentRound % 2)
                {
                    pairings.Add(new Matchup { White = p1, Black = p2 });
                    p1.ColorBalance++; p2.ColorBalance--;
                }
                else
                {
                    pairings.Add(new Matchup { White = p2, Black = p1 });
                    p2.ColorBalance++; p1.ColorBalance--;
                }
            }
        }
    }
}
