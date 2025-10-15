const invoiceStepEnum = {
    Draft: 0,
    Submitted: 1,
    Published: 2,
    Completed: 3,
    PartiallyCompleted: 4,
    Closed: 5,
    Canceled: 6
};
const InvoiceStatusEnum = {
    RequestToSell: 0,
    Completed: 1,
    ReturnDamaged: 2,
    ReturnUnwanted: 3,
    ReturnPartiallyAccepted: 4,
    ReturnPartiallyDamaged: 5,
    ReturnPartiallyDamagedAndAccepted: 6,
};
const InvoicePayTypeEnum = {
    UpFront: 0,
    Partially: 1,
    Free: 2,

};

let requestStatusEnum = {
    Pending: 0,
    Approved: 1,
    Canceled: 2
}

const TreasuryTransactionTypeEnum = {

    Debit: 0,// remove money
    Credit: 1 // add money
}
const TreasuryTransactionFromEnum = {

    Invoice: 0,// remove money
    Stakeholders: 1,// add money
    SalesExpenses: 3, // add money
    Others: 4, // add money
}