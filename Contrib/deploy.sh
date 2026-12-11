set -e

SERVICE="walletvexo.service"

# Restarting WalletVexo service....
sudo systemctl restart $SERVICE
echo "[OK] WalletVexo service was restarted"

# Checking deployment...
sleep 1
systemctl status $SERVICE --no-pager
VEXO_SERVICE_STATUS="$(systemctl is-active $SERVICE)"
if [ "${VEXO_SERVICE_STATUS}" = "active" ]; then
   echo "$SERVICE is running"
else
   echo "$SERVICE is NOT running"
fi
