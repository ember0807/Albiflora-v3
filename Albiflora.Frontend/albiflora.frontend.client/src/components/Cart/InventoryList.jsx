export const CartForm = ({ cart, totals, onSave, ...formProps }) => (
    <section className="cart-list">
        {/* ... верстка состава корзины ... */}
        <div className="totals-block">Себестоимость: {totals.cost} ₽</div>
        <form onSubmit={onSave}>
            {/* ... поля ввода name, price, photo ... */}
            <button disabled={cart.length === 0}>Создать букет</button>
        </form>
    </section>
);