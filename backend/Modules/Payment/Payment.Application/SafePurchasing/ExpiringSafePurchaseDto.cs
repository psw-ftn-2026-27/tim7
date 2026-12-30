namespace Payment.Application.SafePurchasing;

// AmountToLose is the price of the key points completed so far, paid for a tour that is no longer available after the deadline.
public sealed record ExpiringSafePurchaseDto(Guid TourId, string TourName, DateTime Deadline, int MissingKeyPoints, int AmountToLose);
