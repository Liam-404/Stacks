using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stacks_Garrison_Jonae
{
    public class Card
    {
        // Properties for the card's number and suit.
        public string Number { get; set; }
        public string Suit { get; set; }

        // Constructor to initialize a new Card object.
        public Card(string number, string suit)
        {
            Number = number;
            Suit = suit;
        }
    }
}