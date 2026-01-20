namespace StoreDAL.Enums;

public enum OrderStates
{
    NewOrder = 1,
    CancelledByUser = 2,
    CancelledByAdministrator = 3,
    Confirmed = 4,
    MovedToDeliveryCompany = 5,
    InDelivery = 6,
    DeliveredToClient = 7,
    DeliveryConfirmedByClient = 8,
}
