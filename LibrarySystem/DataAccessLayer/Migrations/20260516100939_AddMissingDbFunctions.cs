using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingDbFunctions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR REPLACE FUNCTION calculate_member_fine(member_id INT)
                RETURNS NUMERIC(10,2)
                LANGUAGE sql
                AS $$
                    SELECT COALESCE(SUM(fp.amount), 0)::NUMERIC(10,2)
                    FROM fine_payments fp
                    WHERE fp.member_id = $1 AND fp.paid_status = 'Unpaid';
                $$;

                CREATE OR REPLACE FUNCTION get_available_books_by_category(p_category_id INT)
                RETURNS TABLE (copy_id INT,book_id INT,title VARCHAR,author VARCHAR,category_id INT,category_name VARCHAR,copy_status VARCHAR,date_added TIMESTAMPTZ)
                LANGUAGE sql
                AS $$
                    SELECT bc.copy_id,b.book_id,b.title,b.author,c.category_id,c.category_name,bc.copy_status,bc.date_added
                    FROM book_copies bc
                    INNER JOIN books b ON b.book_id = bc.book_id
                    INNER JOIN book_categories c ON c.category_id = b.category_id
                    WHERE c.category_id = $1 AND bc.copy_status = 'Available'
                    ORDER BY b.title, bc.copy_id;
                $$;

                CREATE OR REPLACE FUNCTION get_member_borrowing_summary(p_member_id INT)
                RETURNS TABLE ( member_id INT,active_borrowings INT, returned_borrowings INT, total_fine NUMERIC(10,2))
                LANGUAGE sql
                AS $$
                    SELECT
                        m.member_id,
                        COALESCE((
                            SELECT COUNT(*)
                            FROM borrowings bo
                            WHERE bo.member_id = m.member_id AND bo.borrowing_status = 'Active'
                        ), 0)::INT AS active_borrowings,
                        COALESCE((
                            SELECT COUNT(*)
                            FROM borrowings bo
                            WHERE bo.member_id = m.member_id
                              AND bo.borrowing_status = 'Returned'
                        ), 0)::INT AS returned_borrowings,
                        COALESCE((
                            SELECT SUM(fp.amount)
                            FROM fine_payments fp
                            WHERE fp.member_id = m.member_id
                        ), 0)::NUMERIC(10,2) AS total_fine
                    FROM members m
                    WHERE m.member_id = $1
                    LIMIT 1;
                $$;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS calculate_member_fine(INT);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS get_available_books_by_category(INT);");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS get_member_borrowing_summary(INT);");
        }
    }
}
