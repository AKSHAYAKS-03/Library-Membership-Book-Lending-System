-- Function to update book copy status on borrowing status change
CREATE OR REPLACE FUNCTION update_copy_status_on_borrowing()
RETURNS TRIGGER AS $$
BEGIN
    IF (TG_OP = 'INSERT') THEN
        IF (NEW.borrowing_status = 'Active') THEN
            UPDATE book_copies
            SET copy_status = 'Borrowed'
            WHERE copy_id = NEW.copy_id;
        END IF;
    ELSIF (TG_OP = 'UPDATE') THEN
        IF (OLD.borrowing_status = 'Active' AND NEW.borrowing_status = 'Returned') THEN
            UPDATE book_copies
            SET copy_status = 'Available'
            WHERE copy_id = NEW.copy_id;
        END IF;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Trigger for borrowings table
DROP TRIGGER IF EXISTS trg_update_copy_status ON borrowings;
CREATE TRIGGER trg_update_copy_status
AFTER INSERT OR UPDATE ON borrowings
FOR EACH ROW
EXECUTE FUNCTION update_copy_status_on_borrowing();
