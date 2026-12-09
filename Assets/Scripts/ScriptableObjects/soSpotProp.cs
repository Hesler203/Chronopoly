using UnityEngine;

[CreateAssetMenu(fileName = "New Property Spot", menuName = "Scriptable Objects/Create Property Spot")]
public class soSpotProp : soSpot
{
	[Header("Property")]
	public Player PropOwner;
	public Sprite SpotBackArt;
	public eLightMask LightMaskGroup;

	public int Price;
	public int[] Rent;
	public int CurrentRent { get; private set; }
	public int IncomeGenerated { get; private set; }
	public soSpotProp[] OtherPropsInGroup;
	public int GroupIncomeGenerated { get; private set; }

	[Header("Building")]
	[Tooltip("Cost to build houses")]
	public int BuildingCost;
	public bool canBuild;
	public bool canSell;
	public int HouseCount;
	public int TotalInvestment { get; private set; }
	public int GroupTotalInvestment { get; private set; }

	[Header("Mortgaging")]
	public int MortgageValue;
	public bool isMortgaged;
	public GameObject MortgagedIcon;

	public override int GetPrice()
	{
		return Price;
	}

	public override int GetRent(int _houseCount)
	{
		CurrentRent = Rent[_houseCount];
		return CurrentRent; //TODO change depending on spotType
	}

	public virtual void AdjustIncomeGenerated(int _income)
	{
		IncomeGenerated += _income;
		GroupIncomeGenerated += _income;
		foreach (soSpotProp prop in OtherPropsInGroup)
		{
			prop.GroupIncomeGenerated = GroupIncomeGenerated;
		}
	}

	public virtual void AdjustTotalInvestment(int _expense)
	{
		TotalInvestment += _expense;
		GroupTotalInvestment += _expense;
		foreach (soSpotProp prop in OtherPropsInGroup)
		{
			prop.GroupTotalInvestment = GroupTotalInvestment;
		}
	}

	public override soSpotProp GetSpotProp()
	{
		return this;
	}

	public virtual soSpotRail GetSpotRail()
	{
		return null;
	}

	public virtual soSpotUtil GetSpotUtil()
	{
		return null;
	}
}
