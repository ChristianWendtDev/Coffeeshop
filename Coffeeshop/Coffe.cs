using System;
using System.Collections.Generic;
using System.Text;

namespace Coffeeshop
{
	public class Coffe
	{
		//instanse felter

		private int _coffeeNumber;
		private string _sort;
		private string _origin;
		private string _roasting;
		private bool _isOrganic;
		private int _weight;
		private double _price;

		//konstruktør

		public Coffe()
		{
			_coffeeNumber = 0;
			_sort = "";
			_origin = "";
			_roasting = "";
			_isOrganic = false;
			_weight = 0;
			_price = 0;
		}

		public Coffe(int coffeeNumber, string sort, string origin, string roasting, bool isOrganic, int weight, double price)
		{
			_coffeeNumber = coffeeNumber;
			_sort = sort;
			_origin = origin;
			_roasting = roasting;
			_isOrganic = isOrganic;
			_weight = weight;
			_price = price;
		}


		public int CoffeeNumber
		{
			get { return _coffeeNumber; } 
			set { _coffeeNumber = value; }
		}
		public string Sort
		{
			get { return _sort; }
			set { _sort = value; }
		}
		public string Origin
		{
			get { return _origin; }
			set { _origin = value; }
		}

		public string Rasting
		{
			get { return _roasting; }
			set { _roasting = value; }
		}

		public bool IsOrganic
		{
			get { return _isOrganic; }
			set { _isOrganic = value; }
		}

		public int Weight
		{
			get { return _weight; }
			set { _weight = value; }
		}
		public double Price
			{ 
			get { return _price; } 
			set { _price = value; } 
			}

		public override string ToString()
		{
			return "CoffeeNumber= " + CoffeeNumber + ", Sort= " + Sort + ", Origin= " + Origin + ", Roasting= " + Rasting + ", IsOrganic= " + IsOrganic + ", weight= " + Weight + ", Price= " + Price;

		}

	}
}
