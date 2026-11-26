using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Coffeeshop
{
	public class CoffeeStore
	{
		private List<Coffe> _coffees;


		public CoffeeStore()
		{
			_coffees = new List<Coffe>();
		}

		public CoffeeStore(List<Coffe> coffees)
		{
			_coffees = coffees;
		}
	
		public void Add(Coffe coffe) 
		{	
			_coffees.Add(coffe); 
		}

		public Coffe GetCoffeByNUmber(int id)
		{
			foreach (Coffe coffe in _coffees)
			{
				if (coffe.CoffeeNumber == id)
				{ return coffe; }
			}
			return null;
			
		}

		public Coffe GetBestOffer()
		{
			Coffe bestOffer = _coffees[0];
			foreach (Coffe coffe in _coffees)
			{
				if (coffe.Price < bestOffer.Price)
				{
					bestOffer = coffe;
				}
			}
			return bestOffer;
		}

		public List<Coffe> AllOrganic()
		{
			List<Coffe>organicCoffees = new List<Coffe>();
			foreach (Coffe coffe in _coffees)
			{
				if (coffe.IsOrganic)
				{
					organicCoffees.Add(coffe);
				}
			}		
			return organicCoffees;
		}

		public List<Coffe> AllRoastings(string roasting)
		{
			List<Coffe> coffees = new List<Coffe>();

			foreach (Coffe coffe in _coffees)
			{
				if (coffe.Rasting == roasting)
				{
					coffees.Add(coffe);
				}
			}
			return coffees;
		}
		


	}
}

