using System;

public class RefillHeartPopupModel
{
    public string PopupTitle { get; set; }
    public int CoinPrice { get; set; }
    public int HeartQuantityByCoin { get; set; }
    public int HeartQuantityByAds { get; set; }
    public bool CloseAfterSuccess { get; set; }
    public bool CloseAfterFailure { get; set; }
    public Action OnRefillSuccess { get; set; }
    public Action OnRefillFailed { get; set; }
}

