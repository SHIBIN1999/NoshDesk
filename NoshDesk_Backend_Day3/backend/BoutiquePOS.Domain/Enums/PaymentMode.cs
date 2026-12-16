namespace BoutiquePOS.Domain.Enums;

public enum PaymentMode
{
    Cash,
    UPI,
    Card,

    // Phase 5 — Returns
    StoreCredit,

    // NoshDesk Day 3 — spec §8 uses "Cash / E-Wallet / Bank Transfer" terminology for the
    // NoshDesk POS payment modal. Added as new values (not renames of UPI/Card) so existing
    // boutique payment rows and terminology are completely unaffected.
    EWallet,
    BankTransfer
}
