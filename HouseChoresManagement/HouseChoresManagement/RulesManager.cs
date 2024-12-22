namespace HouseChoresManagement
{
    public class RulesManager
    {
        private Dictionary<int, string> rulesCollection = new Dictionary<int, string>();
        private int ruleCounter;

        public RulesManager()
        {
            ruleCounter = LastRuleIndex();
        }

        public void AddRule(string newRuleDescriprion)
        {
            this.ruleCounter++;

            rulesCollection.Add(this.ruleCounter, newRuleDescriprion);
            SaveChangesToStorage();
        }


        public void EditRule(int ruleNumber, string newRuleDescriprion)
        {
            if (rulesCollection.ContainsKey(ruleNumber))
            {
                rulesCollection[ruleNumber] = newRuleDescriprion;
            }
            //else?

            SaveChangesToStorage();
        }


        public void DeleteRule(int ruleNumber)
        {
            if (rulesCollection.ContainsKey(ruleNumber))
            {
                rulesCollection.Remove(ruleNumber);
                UpdateIndexes();
            }
            //else?

            SaveChangesToStorage();
        }


        private void UpdateIndexes()
        {
            int counter = 0;
            var updatedRules = new Dictionary<int, string>();

            foreach (var pair in rulesCollection)
            {
                counter++;
                updatedRules[counter] = pair.Value;
            }
            this.ruleCounter = counter;
            this.rulesCollection = updatedRules;
        }


        public Dictionary<int, string> GetStoredRules()
        {
            string filePath = "rules.csv";
            string[] lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] columns = lines[i].Split(',');
                int index = int.Parse(columns[0]);
                string rule = columns[1];

                rulesCollection[index] = rule;
            }

            return rulesCollection;
        }


        private void SaveChangesToStorage()
        {
            try
            {
                string filePath = "rules.csv";
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("Index,Rule");
                    foreach (var entry in rulesCollection)
                    {
                        writer.WriteLine($"{entry.Key},{entry.Value}");
                    }
                    writer.Flush();
                }
                if (!File.Exists(filePath))
                {
                    throw new Exception("Failed to save");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving file: {ex.Message}");
            }
        }

        public int LastRuleIndex()
        {
            string filePath = "rules.csv";
            string[] lines = File.ReadAllLines(filePath);

            string lastLine = lines[lines.Length - 1];
            string[] columns = lastLine.Split(',');

            int lastIndex = int.Parse(columns[0]);

            return lastIndex;
        }

        public Dictionary<int, string> GetRules()
        {
            return rulesCollection;
        }


    }
}

