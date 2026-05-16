using PraksaClient.Helpers;
using PraksaClient.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace PraksaClient.ViewModels
{
    public class BoxSortViewModel
    {
        #region Private fields
        Random _random = new Random();
        #endregion

        #region Public properties
        public ObservableCollection<Box> Boxes { get; } = new ObservableCollection<Box>();
        public ObservableCollection<Box> SortedBoxes { get; } = new ObservableCollection<Box>();
        public ObservableCollection<Box> TallestStack { get; } = new ObservableCollection<Box>();
        public ObservableCollection<ObservableCollection<Box>> MinimumStacksCollection { get; } = new ObservableCollection<ObservableCollection<Box>>();
        #endregion

        #region Commands
        public ICommand GenerateBoxesCommand { get; }
        public ICommand SortBoxesCommand { get; }
        #endregion


        #region Constructors
        public BoxSortViewModel()
        {
            GenerateBoxesCommand = new GenericCommand(GenerateBoxes, CanGenerateBoxes);
            SortBoxesCommand = new GenericCommand(SortBoxes, CanSortBoxes);
        }
         
        #endregion

        #region Private methods
        private void GenerateBoxes()
        {
            Boxes.Clear();

            for(int i=0; i < 10; i++)
            {
               Boxes.Add(new Box()
                {
                    Height = _random.Next(1, 10),
                    Length = _random.Next(1, 10),
                    Width = _random.Next(1, 10)
                });
            }
        }

        private bool CanGenerateBoxes()
        {
            return true;
        }

        private void SortBoxes()
        {
            List<Box> sortedBoxes = Boxes.OrderByDescending(b => b.Width)
                                            .ThenByDescending(b => b.Length)
                                            .ToList();

            SortedBoxes.Clear();

            foreach(Box box in sortedBoxes)
            {
                SortedBoxes.Add(box);
            }

            for(int i=0; i < SortedBoxes.Count; i++)
            {
                Box box = SortedBoxes[i];
            }

            int n = SortedBoxes.Count;
            int[] dp = new int[n];
            int[] parent = new int[n];

            for (int i = 0; i < n; i++)
            {
                dp[i] = SortedBoxes[i].Height;
                parent[i] = -1;
            }

            for (int i = 1; i < n; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (SortedBoxes[i].Width <= SortedBoxes[j].Width &&
                        SortedBoxes[i].Length <= SortedBoxes[j].Length &&
                        dp[i] < dp[j] + SortedBoxes[i].Height)
                    {
                        dp[i] = dp[j] + SortedBoxes[i].Height;
                        parent[i] = j;
                    }
                }
            }

            int maxIndex = 0;
            for (int i = 1; i < n; i++)
            {
                if (dp[i] > dp[maxIndex])
                    maxIndex = i;
            }

            TallestStack.Clear();
            while (maxIndex != -1)
            {
                TallestStack.Add(SortedBoxes[maxIndex]);
                maxIndex = parent[maxIndex];
            }

            var reversed = TallestStack.Reverse().ToList();
            TallestStack.Clear();
            foreach (var box in reversed)
                TallestStack.Add(box);

            MinimumStacks();
            
        }

        private bool CanSortBoxes()
        {
            return Boxes.Count > 0;
        }

        private void MinimumStacks()
        {
            List<List<Box>> stacks = new List<List<Box>>();  

            foreach (Box box in SortedBoxes) 
            {
                bool placed = false;
                foreach (List<Box> stack in stacks) 
                {
                    Box topBox = stack.Last(); 
                    if (box.Width <= topBox.Width && box.Length <= topBox.Length) 
                    {
                        stack.Add(box);
                        placed = true;
                        break;
                    }
                }
                if (!placed)
                {
                    stacks.Add(new List<Box> { box });
                }
            }
            MinimumStacksCollection.Clear();
            foreach (List<Box> stack in stacks)
            {
                ObservableCollection<Box> observableStack = new ObservableCollection<Box>(stack);
                MinimumStacksCollection.Add(observableStack);
            }
        }
        #endregion
    }
}
